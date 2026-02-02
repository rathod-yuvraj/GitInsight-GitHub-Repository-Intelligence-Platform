export default function Health({ health }) {
  return (
    <section>
      <h3>Health</h3>
      <p>Score: {health.score}/100</p>
      <p>Level: {health.level}</p>
      <p>Status: {health.status}</p>
    </section>
  );
}
