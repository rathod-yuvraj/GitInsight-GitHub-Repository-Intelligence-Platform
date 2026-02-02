import { useEffect, useState } from "react";
import { marked } from "marked";
import { getMarkdownReport } from "../api/api";

export default function MarkdownReport({ owner, repo }) {
  const [html, setHtml] = useState("");

  useEffect(() => {
    getMarkdownReport(owner, repo).then(r =>
      setHtml(marked(r.data))
    );
  }, [owner, repo]);

  return (
    <>
      <h3>Analysis Report</h3>
      <div dangerouslySetInnerHTML={{ __html: html }} />
    </>
  );
}
