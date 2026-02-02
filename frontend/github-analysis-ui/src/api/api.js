import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:47511/api",
  headers: { "Content-Type": "application/json" }
});

export const analyzeByName = (owner, name) =>
  api.get(`/repository/analyze/${owner}/${name}`);

export const analyzeByUrl = (url) =>
  api.post(`/repository/analyze`, { repositoryUrl: url });

export const getMarkdownReport = (owner, name) =>
  api.get(`/repository/analyze/${owner}/${name}/report`, {
    headers: { Accept: "text/markdown" }
  });

export default api;
