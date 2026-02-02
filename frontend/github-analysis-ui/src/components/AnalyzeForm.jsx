import { useState } from "react";

export default function AnalyzeForm({ onAnalyze }) {
  const [owner, setOwner] = useState("");
  const [repo, setRepo] = useState("");
  const [url, setUrl] = useState("");

  return (
    <div>
      <h3>Analyze Repository</h3>

      <input placeholder="Owner" onChange={e => setOwner(e.target.value)} />
      <input placeholder="Repo" onChange={e => setRepo(e.target.value)} />
      <button onClick={() => onAnalyze({ owner, repo })}>Analyze</button>

      <hr />

      <input
        placeholder="https://github.com/owner/repo"
        onChange={e => setUrl(e.target.value)}
      />
      <button onClick={() => onAnalyze({ url })}>Analyze by URL</button>
    </div>
  );
}
