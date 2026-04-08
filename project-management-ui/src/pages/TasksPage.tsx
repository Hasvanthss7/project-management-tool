import { useCallback, useEffect, useState } from "react";
import api from "../services/api";
import Toast from "../components/Toast";

type Task = {
  id: number;
  title: string;
  status: string;
  projectId: number;
  description?: string;
  priority?: string;
};
type Project = {
  id: number;
  name: string;
  description: string;
};

const TasksPage = () => {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [title, setTitle] = useState("");
  const [projects, setProjects] = useState<Project[]>([]);
  const [selectedProjectId, setSelectedProjectId] = useState("");
  const [filterProjectId, setFilterProjectId] = useState("");
  const [searchTerm, setSearchTerm] = useState("");
  const [statusFilter, setStatusFilter] = useState("");
  const [editingTaskId, setEditingTaskId] = useState<number | null>(null);
  const [editedTitle, setEditedTitle] = useState("");
  const [toastMessage, setToastMessage] = useState("");
const [toastType, setToastType] = useState<
  "success" | "error"
>("success");

  const fetchTasks = useCallback (async () => {
    const res = await api.get("/Task");
    setTasks(res.data);
  }, []);
  const fetchProjects = useCallback(async() => {
    const res = await api.get("/Project");
    setProjects(res.data);
  }, []);
  const handleEditClick = (task: Task) => {
  setEditingTaskId(task.id);
  setEditedTitle(task.title);
};
const handleSaveEdit = async (task: Task) => {
  try {
    await api.put(`/Task/${task.id}`, {
      title: editedTitle,
      description: task.description ?? "",
      priority: task.priority ?? "medium",
    });

    setEditingTaskId(null);
    setEditedTitle("");

    await fetchTasks();
  } catch (error) {
    console.error("Error updating task", error);
  }
};

  useEffect(() => {
  const loadTasks = async () => {
    await fetchTasks();
    await fetchProjects();
  };

  loadTasks();
}, [fetchTasks, fetchProjects]);

  const handleAddTask = async () => {
    if (!title.trim()) return;

    setToastMessage("Task created successfully");
    setToastType("success");

     setTimeout(() => {
     setToastMessage("");
}, 2000);

    try {
    await api.post("/Task", {
  title,
  status: "todo",
  projectId: Number(selectedProjectId)
});

      setTitle("");
      await fetchTasks();
    } catch (error) {
      console.error("Error adding task", error);
      setToastMessage("Failed to create task");
      setToastType("error");

      setTimeout(() => {
      setToastMessage("");
}, 2000);
    }
  };

  const handleStatusChange = async (
  taskId: number,
  newStatus: string
) => {
  try {
    await api.put(`/Task/${taskId}/status?status=${newStatus}`);

    await fetchTasks();
  } catch (error) {
    console.error("Error updating status", error);
  }
};

const handleDeleteTask = async (taskId: number) => {
  setToastMessage("Task created successfully");
setToastType("success");

setTimeout(() => {
  setToastMessage("");
}, 2000);
  try {
    await api.delete(`/Task/${taskId}`);
    await fetchTasks();
  } catch (error) {
    console.error("Error deleting task", error);
    setToastMessage("Task deleted successfully");
setToastType("success");

setTimeout(() => {
  setToastMessage("");
}, 2000);
  }
};
const filteredTasks = filterProjectId
  ? tasks.filter(
      (task) =>
        task.projectId === Number(filterProjectId)
    )
  : tasks;


  const visibleTasks = filteredTasks.filter((task)=>{
    const matchesSearch = task.title.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesStatus = statusFilter ? task.status === statusFilter : true;
    return matchesSearch && matchesStatus;
  })

   const getStatusClass = (status: string) => {
  switch (status) {
    case "todo":
      return "bg-gray-200 text-gray-700";

    case "in-progress":
      return "bg-yellow-200 text-yellow-800";

    case "done":
      return "bg-green-200 text-green-800";

    default:
      return "bg-gray-200 text-gray-700";
  }
};

  return (
    <div className="p-6">
      <h2 className="text-xl font-bold mb-4">Tasks</h2>

      {/* Add Task */}
      <div>
        
        <form onSubmit={(e) =>{
          e.preventDefault();
          handleAddTask();
        }}
        className="flex gap-3 mb-6"
        >
        <input
          type="text"
          placeholder="Enter task title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          className="border rounded px-3 py-2 flex-1"
        />
        <select
        value={selectedProjectId}
        onChange={(e) => setSelectedProjectId(e.target.value)}
        className="border rouunded px-3 py-2"
        >
          <option value="">Select Project</option>
          {projects.map((project) => (
            <option key={project.id} value={project.id}>{project.name}</option>
          ))}

        </select>
        <button
        type="submit"
          className="bg-blue-500 text-white px-4 py-2 rounded"
        >
          Add Task
        </button>
        </form>
        
      </div>

      <div className="mb-4">
        <select
        value={filterProjectId}
        onChange={(e) => setFilterProjectId(e.target.value)}
        className="border rounded px-3 py-2"
        >
          <option value="">All Projects</option>
          {projects.map((project) => (
            <option key={project.id} value={project.id}>{project.name}</option>
          ))}
        </select>
      </div>

      <div className="flex gap-3 mb-4">
        <input
        type="text"
        placeholder="Search Tasks.."
        value={searchTerm}
        onChange={(e) => setSearchTerm(e.target.value)}
        className="border rounded px-3 py-2 flex-1"
        />
        <select
        value={statusFilter}
        onChange={(e) => setStatusFilter(e.target.value)}
        className="border rounded px-3 py-2"
        >
        <option value="">All Tasks</option>
        <option value="todo">Todo</option>
        <option value="in-progress">In Progress</option>
        <option value="done">Done</option>
        </select>

      </div>
      
<Toast
  message={toastMessage}
  type={toastType}
/>

      {/* Task List */}
      <div className="space-y-3">
        {visibleTasks.map((task) => (
          <div
            key={task.id}
            className="bg-white p-4 rounded shadow flex justify-between items-center"
          >
            <div className="flex-1">
            {editingTaskId === task.id ? (
  <input
    value={editedTitle}
    onChange={(e) => setEditedTitle(e.target.value)}
    className="border rounded px-2 py-1"
  />
) : (
  <span>{task.title}</span>
)}
            </div>
            <div className="flex items-center gap-3">
          <select
  value={task.status}
  onChange={(e) =>
    handleStatusChange(task.id, e.target.value)
  }
  className={`border rounded px-4 py-1 w-36 ${getStatusClass(task.status)}`}
>
  <option value="todo">Todo</option>
  <option value="in-progress">In Progress</option>
  <option value="done">Done</option>
</select>
{editingTaskId === task.id ? (
  <button
    onClick={() => handleSaveEdit(task)}
    className="bg-green-500 text-white px-3 py-1 rounded"
  >
    Save
  </button>
) : (
  <button
    onClick={() => handleEditClick(task)}
    className="bg-blue-500 text-white px-3 py-1 rounded"
  >
    Edit
  </button>
)}
    <button
  onClick={() => {
    handleDeleteTask(task.id);
  }}
  className="bg-red-500 text-white px-3 py-1 rounded"
>
  Delete
</button>
</div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default TasksPage;