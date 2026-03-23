using UnityEngine;
using FootballAI.FootballCore;

namespace BehaviorTree.Runtime
{
    public class TaskPassBall : ActionNode
    {
        public TaskPassBall(FootballBlackboard blackboard) : base(blackboard)
        {
        }

        public override NodeState Evaluate()
        {
            GameObject target = Blackboard.BestPassTarget;
            if (target == null) return NodeState.FAILURE;
            BallController ballCtrl = MatchManager.Instance.BallController;
            // 设置传球目标锁定（通过 Context）
            Blackboard.MatchContext.SetPassTarget(target);
            ballCtrl.KickTo(Blackboard.Owner, target.transform.position, Blackboard.Stats.PassingSpeed);
            Blackboard.IsStunned = true;
            Blackboard.StunTimer = Blackboard.PassStunDuration;
            return NodeState.SUCCESS;
        }
    }
}
