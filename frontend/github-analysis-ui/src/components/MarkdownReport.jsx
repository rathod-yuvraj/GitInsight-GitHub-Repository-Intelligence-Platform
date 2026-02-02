import { useEffect, useState } from "react";
// import { marked } from "marked";
import {marked } from "./Metrics"
import { getMarkdownReport } from "../api/api";

export default function MarkdownReport({ owner, name }) {
  const [html, setHtml] = useState("");

  useEffect(() => {
    getMarkdownReport(owner, name).then(res =>
      setHtml(marked(res.data))
    );
  }, [owner, name]);

  return (
    <section>
      <h3>Markdown Report</h3>
      <div dangerouslySetInnerHTML={{ __html: html }} />
    </section>
  );
}
