import { PieChart, Pie, Cell, ResponsiveContainer } from "recharts";

export default function HealthScoreChart({ health }) {
  if (!health) return null;

  const data = [
    { name: "Score", value: health.score },
    { name: "Remaining", value: 100 - health.score }
  ];

  const color =
    health.score >= 80 ? "#00C49F" :
    health.score >= 60 ? "#FFBB28" :
    "#FF4D4F";

  return (
    <div style={{ width: 250, height: 250 }}>
      <h3>Health Score</h3>

      <ResponsiveContainer>
        <PieChart>
          <Pie
            data={data}
            innerRadius={60}
            outerRadius={80}
            dataKey="value"
            startAngle={90}
            endAngle={-270}
          >
            <Cell fill={color} />
            <Cell fill="#eee" />
          </Pie>
        </PieChart>
      </ResponsiveContainer>

      <h2 style={{ textAlign: "center" }}>{health.score}/100</h2>
    </div>
  );
}
