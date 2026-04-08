import { useEffect, useState } from "react";
import api from "../services/api";
import StatsCard from "../components/StatsCard";

const DashboardPage = () => {
  const [stats, setStats] = useState({
    todo: 0,
    inProgress: 0,
    done: 0,
  });
const [projectCount, setProjectCount] = useState(0);

  useEffect(() => {
  const fetchStats = async () => {
    const [taskRes, projectRes] = await Promise.all([
      api.get("/Task/analytics/status-count"),
      api.get("/Project"),
    ]);

    setStats(taskRes.data);
    setProjectCount(projectRes.data.length);
  };

  fetchStats();
}, []);

  return (
    <div className="p-6 grid grid-cols-3 gap-6">
      <StatsCard
  title="Projects"
  value={projectCount}
/>
  <StatsCard
    title="Total Tasks"
    value={stats.todo + stats.inProgress + stats.done}
  />

  <StatsCard
    title="In Progress"
    value={stats.inProgress}
  />

  <StatsCard
    title="Completed"
    value={stats.done}
  />
</div>
  );
};

export default DashboardPage;