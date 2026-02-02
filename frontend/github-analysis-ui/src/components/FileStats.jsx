import TreeView from "./TreeView";

export default function FileStats({ stats }) {
  return (
    <>
      <h3>File Statistics</h3>
      <p>Total Files: {stats.totalFiles}</p>
      <p>Total Directories: {stats.totalDirectories}</p>
      <p>Image Files: {stats.imageFileCount}</p>

      <h4>Repository Tree</h4>
      <TreeView nodes={stats.tree} />
    </>
  );
}
