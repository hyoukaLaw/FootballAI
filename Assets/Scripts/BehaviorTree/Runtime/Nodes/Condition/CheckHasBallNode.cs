using UnityEngine; // 为了使用 GameObject 比较
using FootballAI.FootballCore;

namespace BehaviorTree.Runtime
{
    public class CheckHasBallNode : ConditionalNode
    {
        // 构造函数透传黑板引用
        public CheckHasBallNode(FootballBlackboard blackboard) : base(blackboard)
        {
        }

        public override NodeState Evaluate()
        {
            // 核心逻辑：
            // 比较 "全场谁拿着球" (BallHolder) 和 "我是谁" (Owner)
            // 这里的 Owner 是在 PlayerAI 初始化黑板时赋值的自身 GameObject
            if (Blackboard.MatchContext.GetBallHolder() == Blackboard.Owner)
            {
                return NodeState.SUCCESS;
            }
            else
            {
                return NodeState.FAILURE;
            }
        }
    }
}
