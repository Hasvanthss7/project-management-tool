import { useState } from 'react';
import api from '../services/api';
import { useNavigate } from 'react-router-dom';



const LoginPage = () => {

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();

  const handleLogin = async (
    e: React.FormEvent
  ) =>{
   e.preventDefault();
    
    try{
      const response = await api.post("Users/login",{email, password});
      const token = response.data.token;
      localStorage.setItem("token", token);
      navigate("/dashboard");
    }
    catch (error){
      console.error("Login failed", error)
    }
  };
  return (
     <div className="h-screen flex items-center justify-center bg-gray-100">
      <div className="bg-white p-8 rounded-lg shadow w-80">
        <h2 className="text-xl font-bold mb-6">Login</h2>
        <form onSubmit={handleLogin}>
        <input type='email'
        placeholder='email'
        className='w-full mb-4 p-2 border rounded'
        value={email}
        onChange={(e) => setEmail(e.target.value)} />
        <div className="relative w-full">
  <input
    type={showPassword ? "text" : "password"}
    value={password}
    onChange={(e) => setPassword(e.target.value)}
    placeholder="Password"
    className="border rounded px-3 py-2 w-full pr-10"
  />

  <button
    type="button"
    onClick={() => setShowPassword(!showPassword)}
    className="absolute right-3 top-1/2 -translate-y-1/2"
  >
    {showPassword ? "👁️" : "🙈"}
  </button>
</div>
        <button onClick={handleLogin} className='w-full bg-blue-600 text-white p-2 rounded hover:bg-blue-700'>Login</button>
           </form> </div>
    </div>
  )
}

export default LoginPage