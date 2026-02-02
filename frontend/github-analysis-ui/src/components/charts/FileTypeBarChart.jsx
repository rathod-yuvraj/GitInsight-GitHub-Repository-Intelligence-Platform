import { BarChart, Bar, XAxis, YAxis, Tooltip } from "recharts";

export default function FileTypeBarChart({ types }) {
  const data = Object.entries(types).map(([k, v]) => ({
    type: k,
    count: v
  }));

  return (
    <>
      <h3>File Types</h3>
      <BarChart width={600} height={300} data={data}>
        <XAxis dataKey="type" />
        <YAxis />
        <Tooltip />
        <Bar dataKey="count" />
      </BarChart>
    </>
  );
}
