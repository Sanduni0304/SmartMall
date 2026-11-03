
import { useEffect, useState } from "react";
import api from "./api/axios";
import "./App.css";

function App() {
  const [status, setStatus] = useState("Connecting...");
  const [apiData, setApiData] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const testConnection = async () => {
      try {
        setStatus("Connecting to SmartMall API...");

        const response = await api.get("/api/health");

        setApiData(response.data);
        setStatus("Connected successfully!");
        setError("");
      } catch (err) {
        setStatus("Connection failed");
        setError(err.message);
        console.error("API Error:", err);
      }
    };

    testConnection();
  }, []);

  return (
    <main style={{ padding: "30px", fontFamily: "Arial", textAlign: "center" }}>
      <h1>SmartMall Mobile</h1>

      <h2>API Connection Test</h2>

      <p>{status}</p>

      {apiData && (
        <div>
          <h3>Backend Response</h3>
          <pre>{JSON.stringify(apiData, null, 2)}</pre>
        </div>
      )}

      {error && (
        <p style={{ color: "red" }}>
          Error: {error}
        </p>
      )}
    </main>
  );
}

export default App;
