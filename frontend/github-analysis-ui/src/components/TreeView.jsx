export default function TreeView({ nodes }) {
  return (
    <ul>
      {nodes.map((n, i) => (
        <li key={i}>
          {n.isDirectory ? "📁" : "📄"} {n.name}
          {n.children?.length > 0 && <TreeView nodes={n.children} />}
        </li>
      ))}
    </ul>
  );
}
