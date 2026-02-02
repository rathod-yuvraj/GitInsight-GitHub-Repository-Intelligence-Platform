import { useState } from "react";
import { analyzeByName, analyzeByUrl, getFileStats } from "../api/api";

import AnalyzeForm from "../components/AnalyzeForm";
import RepoOverview from "../components/RepoOverview";
import Health from "../components/Health";
import Metrics from "../components/Metrics";
import Languages from "../components/Languages";
import MarkdownReport from "../components/MarkdownReport";
import FileStats from "../components/FileStats";
import RepositoryMetadata from "../components/RepositoryMetadata";


import LanguagePieChart from "../components/charts/LanguagePieChart";
import ActivityBarChart from "../components/charts/ActivityBarChart";
import HealthScoreChart from "../components/charts/HealthScoreChart";
import FileTypeBarChart from "../components/charts/FileTypeBarChart";

export default function Dashboard() {
  const [data, setData] = useState(null);
  const [files, setFiles] = useState(null);
  const [error, setError] = useState("");

  const analyze = async ({ owner, repo, url }) => {
    try {
      setError("");
      const res = url
        ? await analyzeByUrl(url)
        : await analyzeByName(owner, repo);

      setData(res.data);

      const [o, r] = res.data.repository.fullName.split("/");
      const filesRes = await getFileStats(o, r);
      setFiles(filesRes.data);
    } catch {
      setError("Failed to analyze repository");
    }
  };

  return (
    <>
      <AnalyzeForm onAnalyze={analyze} />
      {error && <p style={{ color: "red" }}>{error}</p>}

      {data && (
        <>
          <RepoOverview repo={data.repository} />
          <Health health={data.health} />

          <div className="grid">
            <HealthScoreChart health={data.health} />
            <ActivityBarChart metrics={data.metrics} />
          </div>

          <LanguagePieChart languages={data.languages} />
          <Metrics metrics={data.metrics} />
          <Languages languages={data.languages} />

          {files && (
            <>
              <FileTypeBarChart types={files.fileTypeCounts} />
              <FileStats stats={files} />
            </>
          )}

          <MarkdownReport
            owner={data.repository.fullName.split("/")[0]}
            repo={data.repository.fullName.split("/")[1]}
          />
        </>
      )}

      {data && (
  <>
   <h3>Reopsitory Metadata </h3>
    <RepositoryMetadata repo={data.repository} />
    {/* other components */}
  </>
)}
    </>
  );
 
}
