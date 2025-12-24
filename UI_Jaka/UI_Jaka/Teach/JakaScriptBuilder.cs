using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_Jaka.Teach
{
    public static class JakaScriptBuilder
    {
        public static string Build(IEnumerable<TeachPoint> points)
        {
            var sb = new StringBuilder();

            sb.AppendLine("def main():");

            foreach (var p in points)
            {
                if (p.IsJoint)
                {
                    sb.AppendLine(
                        $"  movej([{string.Join(",", p.Joint)}], v={p.Speed})"
                    );
                }
                else
                {
                    sb.AppendLine(
                        $"  movel([{string.Join(",", p.Pose)}], v={p.Speed})"
                    );
                }
            }

            sb.AppendLine("end");
            return sb.ToString();
        }
    }
}
