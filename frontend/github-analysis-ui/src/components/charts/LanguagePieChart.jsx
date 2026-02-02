import { PieChart, Pie, Cell, Tooltip, Legend, ResponsiveContainer } from "recharts";

const COLORS = ["#0088FE", "#00C49F", "#FFBB28", "#FF8042", "#AA46BE"];

export default function LanguagePieChart({ languages }) {
  if (!languages || languages.length === 0) return null;

  return (
    <div style={{ width: "100%", height: 300 }}>
      <h3>Language Distribution</h3>

      <ResponsiveContainer>
        <PieChart>
          <Pie
            data={languages}
            dataKey="percentage"
            nameKey="name"
            outerRadius={100}
            label
          >
            {languages.map((_, index) => (
              <Cell key={index} fill={COLORS[index % COLORS.length]} />
            ))}
          </Pie>
          <Tooltip />
          <Legend />
        </PieChart>
      </ResponsiveContainer>
    </div>
  );
}
