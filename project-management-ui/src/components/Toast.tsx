type ToastProps = {
  message: string;
  type?: "success" | "error";
};

const Toast = ({
  message,
  type = "success",
}: ToastProps) => {
  if (!message) return null;

  return (
    <div
      className={`mb-4 px-4 py-2 rounded text-white ${
        type === "success"
          ? "bg-green-500"
          : "bg-red-500"
      }`}
    >
      {message}
    </div>
  );
};

export default Toast;