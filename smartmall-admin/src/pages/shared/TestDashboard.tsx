import { useAuth } from "../../hooks/useAuth";
import { ROLE_LABELS } from "../../constants/roles";
import { LogOut, ShieldCheck } from "lucide-react";

export default function TestDashboard() {

  const { user, logout } = useAuth();

  if (!user) return null;

  return (

    <div className="min-h-screen bg-slate-100 p-10">

      <div className="max-w-3xl mx-auto bg-white
        rounded-2xl border border-slate-200 p-8">

        <ShieldCheck
          size={40}
          className="text-green-600 mb-4"
        />

        <h1 className="text-3xl font-bold mb-2">

          {ROLE_LABELS[user.role]} Dashboard

        </h1>

        <p className="text-green-600 mb-8">

          Authentication successful

        </p>

        <div className="space-y-4 text-slate-700">

          <p>Full Name: {user.fullName}</p>

          <p>Username: {user.username}</p>

          <p>Email: {user.email}</p>

          <p>Role: {ROLE_LABELS[user.role]}</p>

        </div>

        <button
          onClick={logout}
          className="mt-8 flex items-center gap-2
          bg-red-600 text-white px-5 py-3 rounded-lg"
        >

          <LogOut size={18} />
          Logout

        </button>

      </div>

    </div>
  );
}