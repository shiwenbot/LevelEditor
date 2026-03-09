using System.Collections;
using MaxyGames.UNode;
using UnityEngine;

namespace MaxyGames.UNode.Nodes {
    [NodeMenu("Level System", "Wait Condition", IsCoroutine = true, hasFlowInput = true, hasFlowOutput = true)]
    public class WaitConditionNode : CoroutineNode {
        public ValueInput conditionType { get; set; }
        public ValueInput requiredValue { get; set; }

        protected override void OnRegister() {
            base.OnRegister();
            conditionType = ValueInput<WaitConditionType>(nameof(conditionType), WaitConditionType.CoinsReach);
            requiredValue = ValueInput<int>(nameof(requiredValue), 0);
        }

        protected override IEnumerator OnExecutedCoroutine(Flow flow) {
            var type = conditionType.GetValue<WaitConditionType>(flow);
            var required = requiredValue.GetValue<int>(flow);

            switch (type) {
                case WaitConditionType.CoinsReach:
                    yield return new WaitUntil(() => CoinManager.Instance.Coins >= required);
                    break;
            }
        }

        protected override string GenerateFlowCode() {
            // 生成条件表达式：CoinManager.Instance.Coins >= requiredValue
            var condition = CG.Compare(
                CG.Access(typeof(CoinManager), "Instance", "Coins"),
                CG.Value(requiredValue),
                ComparisonType.GreaterThanOrEqual
            );

            // 生成 switch case 内容：yield return new WaitUntil(() => ...); break;
            var coinsReachCase = CG.Flow(
                CG.YieldReturn(CG.New(typeof(WaitUntil), CG.SimplifiedLambda(condition))),
                "break;"
            );

            // 生成 switch 语句
            var switchCode = CG.Switch(
                CG.Value(conditionType),
                new[] { CG.Type(typeof(WaitConditionType)) + "." + nameof(WaitConditionType.CoinsReach) },
                new[] { coinsReachCase }
            );

            return CG.Flow(
                switchCode,
                CG.FlowFinish(enter, exit)
            );
        }

        public override string GetRichName() {
            return $"Wait Condition: {conditionType.GetRichName()} >= {requiredValue.GetRichName()}";
        }
    }
}
