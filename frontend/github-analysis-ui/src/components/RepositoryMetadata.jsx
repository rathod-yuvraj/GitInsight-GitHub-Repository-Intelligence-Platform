export default function RepositoryMetadata({ repo }) {
  if (!repo) return null;

  return (
    <section className="card">
      <h2>📦 Repository Metadata</h2>

      <h3>
        <a href={repo.url} target="_blank" rel="noreferrer">
          {repo.fullName}
        </a>
      </h3>

      <p>{repo.description || "No description provided."}</p>

      <div className="meta-grid">
        <Meta label="Visibility" value={repo.isPrivate ? "Private" : "Public"} />
        <Meta label="Status" value={repo.isArchived ? "Archived" : "Active"} />
        <Meta label="Default Branch" value={repo.defaultBranch} />
        <Meta label="License" value={repo.license || "Not specified"} />
        <Meta label="Homepage" value={repo.homepage || "—"} />
      </div>

      <div className="stats-row">
        <Stat label="⭐ Stars" value={repo.stars} />
        <Stat label="🍴 Forks" value={repo.forks} />
        <Stat label="👀 Watchers" value={repo.watchers} />
        <Stat label="🐞 Open Issues" value={repo.openIssues} />
      </div>

      <div className="dates">
        <p>📅 Created: {formatDate(repo.createdAt)}</p>
        <p>🕒 Updated: {formatDate(repo.updatedAt)}</p>
        {repo.lastPushedAt && (
          <p>🚀 Last Push: {formatDate(repo.lastPushedAt)}</p>
        )}
      </div>

      {repo.topics?.length > 0 && (
        <div className="topics">
          {repo.topics.map(t => (
            <span key={t} className="topic-tag">
              {t}
            </span>
          ))}
        </div>
      )}
    </section>
  );
}

// ---------------- helpers ----------------

function Meta({ label, value }) {
  return (
    <div>
      <strong>{label}</strong>
      <div>{value}</div>
    </div>
  );
}

function Stat({ label, value }) {
  return (
    <div className="stat">
      <strong>{label}</strong>
      <div>{value}</div>
    </div>
  );
}

function formatDate(date) {
  return new Date(date).toLocaleDateString();
}
