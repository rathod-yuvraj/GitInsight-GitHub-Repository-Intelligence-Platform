import { useState } from "react";
import { analyzeByName, analyzeByUrl } from "../api/api";
import AnalyzeForm from "../components/AnalyzeForm";
import RepoOverview from "../components/RepoOverview";
import Languages from "../components/Languages";
import Metrics from "../components/Metrics";
import Health from "../components/Health";
import MarkdownReport from "../components/MarkdownReport";




import LanguagePieChart from "../components/charts/LanguagePieChart";
import ActivityBarChart from "../components/charts/ActivityBarChart";
import HealthScoreChart from "../components/charts/HealthScoreChart";

export default function Dashboard() {
  const [data, setData] = useState(null);
  const [error, setError] = useState("");

  const analyze = async ({ owner, name, url }) => {
    try {
      setError("");
      const res = url
        ? await analyzeByUrl(url)
        : await analyzeByName(owner, name);
      setData(res.data);
    } catch (e) {
      setError("Failed to analyze repository");
    }
  };

  return (
    <div style={{ padding: 20 }}>
      <h1>GitHub Analysis Dashboard</h1>
      <AnalyzeForm onAnalyze={analyze} />

      {error && <p style={{ color: "red" }}>{error}</p>}

      {data && (
        <>
          <RepoOverview repo={data.repository} />
          <Health health={data.health} />
          <Metrics metrics={data.metrics} />
          <Languages languages={data.languages} />
          <MarkdownReport
            owner={data.repository.fullName.split("/")[0]}
            name={data.repository.fullName.split("/")[1]}
          />
        </>
      )}

      <h3>Chart and graph</h3>
      {data && (
  <>
    <RepoOverview repo={data.repository} />
    <Health health={data.health} />

    <div style={{ display: "flex", gap: 40, flexWrap: "wrap" }}>
      <HealthScoreChart health={data.health} />
      <ActivityBarChart metrics={data.metrics} />
    </div>

    <LanguagePieChart languages={data.languages} />
    <Metrics metrics={data.metrics} />
    <Languages languages={data.languages} />
    <MarkdownReport
      owner={data.repository.fullName.split("/")[0]}
      name={data.repository.fullName.split("/")[1]}
    />
  </>
)}

    </div>
  );
}
