import { useState } from "react";

export default function AnalyzeForm({ onAnalyze }) {
  const [owner, setOwner] = useState("");
  const [name, setName] = useState("");
  const [url, setUrl] = useState("");

  return (
    <div>
      <h3>Analyze by Owner / Repo</h3>
      <input placeholder="owner" value={owner} onChange={e => setOwner(e.target.value)} />
      <input placeholder="repo" value={name} onChange={e => setName(e.target.value)} />
      <button onClick={() => onAnalyze({ owner, name })}>Analyze</button>

      <hr />

      <h3>Analyze by URL</h3>
      <input
        placeholder="https://github.com/owner/repo"
        value={url}
        onChange={e => setUrl(e.target.value)}
      />
      <button onClick={() => onAnalyze({ url })}>Analyze</button>
    </div>
  );
}
