export default function Metrics({ metrics }) {
  return (
    <section>
      <h3>Metrics</h3>
      <ul>
        <li>Total Commits: {metrics.totalCommits}</li>
        <li>Total PRs: {metrics.totalPullRequests}</li>
        <li>Updates/Month: {metrics.updatesPerMonth}</li>
      </ul>
    </section>
  );
}
