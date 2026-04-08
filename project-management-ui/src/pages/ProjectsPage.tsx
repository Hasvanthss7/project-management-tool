import { useCallback, useEffect, useState } from "react";
import api from "../services/api";
import { jwtDecode } from "jwt-decode";
import Toast from "../components/Toast";

type Project = {
  id: number;
  name: string;
  description: string;
};
type TokenType = {
  userId: string;
  email?: string;
};  

const ProjectsPage = () => {
  const [projects, setProjects] = useState<Project[]>([]);
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [toastMessage, setToastMessage] = useState("");
  const [toastType, setToastType] = useState<
  "success" | "error"
>("success");

const fetchProjects = useCallback(async () => {
  const res = await api.get("/Project");
  setProjects(res.data);
}, []);

 useEffect(() => {
  const loadProjects = async () => {
    await fetchProjects();
  };

  loadProjects();
}, [fetchProjects]);

const handleDeleteProject = async (projectId: number) => {
  const confirmDelete = window.confirm(
    "Are you sure you want to delete this project?"
  );

  if (!confirmDelete) return;
  setToastMessage("Project deleted successfully");
setToastType("success");

setTimeout(() => {
  setToastMessage("");
}, 2000);
  try {
    await api.delete(`/Project/${projectId}`);
    await fetchProjects();
  } catch (error) {
    console.error("Error deleting project", error);
    setToastMessage("Something went wrong");
setToastType("error");

setTimeout(() => {
  setToastMessage("");
}, 2000);
  }
};

  const handleAddProject = async () => {
    if (!name.trim()) return;
    setToastMessage("Project created successfully");
    setToastType("success");
    setTimeout(() => {
    setToastMessage("");
}, 2000);
    try {
       const token = localStorage.getItem("token");

    if (!token) {
      console.error("No token found");
      return;
    }

    const decoded = jwtDecode<TokenType>(token);
      await api.post("/Project", {
        name,
        description,
        createdBy: Number(decoded.userId)
      });

      setName("");
      setDescription("");
      await fetchProjects();
    } catch (error) {
      console.error("Error creating project", error);
    }
  };

  return (
    <div className="p-6">
      <h2 className="text-xl font-bold mb-4">Projects</h2>

      {/* Create Project */}
      <div>
        <Toast
  message={toastMessage}
  type={toastType}
/>
        <form onSubmit={(e) =>{
          e.preventDefault();
          handleAddProject();
        }}
         className="space-y-3 mb-6"
        >
        <input
          type="text"
          placeholder="Project name"
          value={name}
          onChange={(e) => setName(e.target.value)}
          className="border rounded px-3 py-2 w-full"
        />

        <textarea
          placeholder="Project description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          className="border rounded px-3 py-2 w-full"
        />

        <button
        type="submit"
          className="bg-blue-500 text-white px-4 py-2 rounded"
        >
          Create Project
        </button>
        </form>
      </div>

      {/* Project List */}
      
<div className="space-y-3">
  {projects.map((project) => (
    <div
      key={project.id}
      className="bg-white p-4 rounded shadow flex justify-between items-start"
    >
      <div>
        <h3 className="font-semibold">{project.name}</h3>
        <p className="text-gray-500">
          {project.description}
        </p>
      </div>

      <button
        onClick={() => handleDeleteProject(project.id)}
        className="bg-red-500 text-white px-3 py-1 rounded"
      >
        Delete
      </button>
    </div>
  ))}
</div>
    </div>
  );
};

export default ProjectsPage;