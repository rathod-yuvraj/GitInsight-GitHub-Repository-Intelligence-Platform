import { BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer } from "recharts";

export default function ActivityBarChart({ metrics }) {
  if (!metrics) return null;

  const data = [
    { name: "Commits", value: metrics.totalCommits },
    { name: "PRs", value: metrics.totalPullRequests },
    { name: "Issues", value: metrics.totalIssues }
  ];

  return (
    <div style={{ width: "100%", height: 300 }}>
      <h3>Repository Activity</h3>

      <ResponsiveContainer>
        <BarChart data={data}>
          <XAxis dataKey="name" />
          <YAxis />
          <Tooltip />
          <Bar dataKey="value" />
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}
