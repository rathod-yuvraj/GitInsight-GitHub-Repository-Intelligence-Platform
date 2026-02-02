export default function RepoOverview({ repo }) {
  return (
    <section>
      <h2>{repo.fullName}</h2>
      <p>{repo.description}</p>
      ⭐ {repo.stars} | 🍴 {repo.forks} | 🐞 {repo.openIssues}
    </section>
  );
}
