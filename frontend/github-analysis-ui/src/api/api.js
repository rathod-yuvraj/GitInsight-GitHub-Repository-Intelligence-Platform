import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:47511/api",
  headers: { "Content-Type": "application/json" }
});

export const analyzeByName = (owner, repo) =>
  api.get(`/repository/analyze/${owner}/${repo}`);

export const analyzeByUrl = (url) =>
  api.post(`/repository/analyze`, { repositoryUrl: url });

export const getFileStats = (owner, repo) =>
  api.get(`/repository/files/${owner}/${repo}`);

export const getMarkdownReport = (owner, repo) =>
  api.get(`/repository/analyze/${owner}/${repo}/report`, {
    headers: { Accept: "text/markdown" }
  });

export default api;
