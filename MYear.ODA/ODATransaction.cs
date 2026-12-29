/* 目前的分布式事务解决方案是二阶段提交（PreCommit、doCommit）或三阶段提交（CanCommit、PreCommit、doCommit）。
 * 跨库事务一般都是数据库层面考虑。
*/
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Timers;

namespace MYear.ODA
{
    /// <summary>
    /// ODA事务(环境事务）
    /// </summary>
    public class ODATransaction
    {
        private enum TranState
        {
            None,
            Active,
            Commit,
            Rollback
        }

        private readonly object _sync = new object();
        private System.Timers.Timer Tim = null;
        private TranState _state = TranState.None;

        /// <summary>
        /// 在事务中最近锁定数据库资源
        /// </summary>
        public string LastTranObject { get; set; }
        public event Action DoCommit;
        public event Action DoRollBack;
        public event Action<ODATransaction> DoTimeOut;
        public string TransactionId { get; private set; }
        public bool IsTimeout { get; private set; } = false;
        public bool IsBegined
        {
            get
            {
                lock (_sync)
                    return _state == TranState.Active;
            }
        }

        /// <summary>
        /// 环境事务
        /// </summary>
        public ODATransaction()
        {
            TransactionId = Guid.NewGuid().ToString("N");
        }

        /// <summary>
        /// 开启事务，超时回滚，避免死锁发生时一直锁定资源
        /// </summary>
        /// <param name="TimeOut">超时秒数；小于或等于 0 时不启用超时计时器</param>
        public void Begin(int TimeOut)
        {
            lock (_sync)
            {
                if (_state != TranState.None)
                    throw new ODAException(30021, "Transaction had begun!");
                _state = TranState.Active;
                IsTimeout = false;
                LastTranObject = null;
                try
                {
                    if (TimeOut > 0)
                    {
                        Tim = new System.Timers.Timer(TimeOut * 1000.0);
                        Tim.AutoReset = false;
                        Tim.Elapsed += Tim_Elapsed;
                        Tim.Start();
                    }
                }
                catch
                {
                    System.Timers.Timer failedTimer = Tim;
                    Tim = null;
                    _state = TranState.None;
                    DisposeTimer(failedTimer);
                    throw;
                }
            }
        }

        private void Tim_Elapsed(object sender, ElapsedEventArgs e)
        {
            System.Timers.Timer timer;
            lock (_sync)
            {
                if (_state != TranState.Active || !ReferenceEquals(sender, Tim))
                    return;
                _state = TranState.Rollback;
                IsTimeout = true;
                timer = Tim;
                Tim = null;
            }

            DisposeTimer(timer);
            try
            {
                // Notify only after the state and timeout flag are visible.
                DoTimeOut?.Invoke(this);
            }
            catch
            {
                // A timeout callback must never prevent the database rollback.
            }
            try
            {
                // Timed-out transactions only roll back. No commit handler can run.
                Complete(tree => tree.DoRollBack);
            }
            catch
            {
                // Exceptions on a timer thread would otherwise become unhandled.
            }
            finally
            {
                FinishCompletion();
            }
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void Commit()
        {
            BeginCompletion(TranState.Commit);
            try
            {
                Complete(tree => tree.DoCommit);
            }
            finally
            {
                FinishCompletion();
            }
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void RollBack()
        {
            BeginCompletion(TranState.Rollback);
            try
            {
                Complete(tree => tree.DoRollBack);
            }
            finally
            {
                FinishCompletion();
            }
        }

        private void BeginCompletion(TranState nextState)
        {
            System.Timers.Timer timer;
            lock (_sync)
            {
                if (_state != TranState.Active)
                    throw new ODAException(30031, "No Transaction Begined");
                _state = nextState;
                timer = Tim;
                Tim = null;
            }
            DisposeTimer(timer);
        }

        private void Complete(Func<ODATransaction, Action> selectHandlers)
        {
            Action handlers = selectHandlers(this);
            if (handlers == null)
                return;

            List<Exception> errors = new List<Exception>();
            foreach (Delegate item in handlers.GetInvocationList())
            {
                try
                {
                    ((Action)item)();
                }
                catch (Exception ex)
                {
                    errors.Add(ex);
                }
            }
            if (errors.Count == 1)
                ExceptionDispatchInfo.Capture(errors[0]).Throw();
            if (errors.Count > 1)
                throw new AggregateException("One or more transaction participants failed.", errors);
        }

        private void FinishCompletion()
        {
            lock (_sync)
            {
                DoCommit = null;
                DoRollBack = null;
                DoTimeOut = null;
                LastTranObject = null;
                _state = TranState.None;
            }
        }

        private static void DisposeTimer(System.Timers.Timer timer)
        {
            if (timer == null)
                return;
            timer.Stop();
            timer.Dispose();
        }
    }
}
