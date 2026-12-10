import { useState } from "react";
import type { FormEvent } from "react";

import axios from "axios";
import { useNavigate } from "react-router-dom";

import {
  Building2,
  ShieldCheck,
  Store,
  MapPin,
  User,
  Lock,
  Eye,
  EyeOff,
  LoaderCircle,
  AlertCircle,
} from "lucide-react";

import { useAuth } from "../../hooks/useAuth";
import { ROLE_DASHBOARDS } from "../../constants/roles";

export default function LoginPage() {

  const { login } = useAuth();
  const navigate = useNavigate();

  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  const [showPassword, setShowPassword] =
    useState(false);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ) => {

    event.preventDefault();
    setError("");

    if (!username.trim() || !password) {
      setError("Please enter your username and password.");
      return;
    }

    try {

      setLoading(true);

      const user = await login({
        username: username.trim(),
        password,
      });

      navigate(ROLE_DASHBOARDS[user.role], {
        replace: true,
      });

    } catch (err) {

      if (axios.isAxiosError(err)) {

        if (err.response?.status === 401) {

          setError("Invalid username or password.");

        } else if (!err.response) {

          setError(
            "Unable to connect to the server."
          );

        } else {

          setError("Login failed. Please try again.");

        }

      } else {

        setError("An unexpected error occurred.");

      }

    } finally {

      setLoading(false);

    }
  };

  const features = [
    {
      icon: Store,
      title: "Business Management",
    },
    {
      icon: MapPin,
      title: "Indoor Navigation",
    },
    
    {
      icon: ShieldCheck,
      title: "Secure Administration",
    },
  ];

  return (

    <div className="min-h-screen grid lg:grid-cols-2">

      {/* Left Section */}

      <section className="hidden lg:flex flex-col
        justify-between bg-slate-900 text-white
        p-14 xl:p-20">

        <div className="flex items-center gap-4">

          <div className="bg-blue-600 p-3 rounded-xl">
            <Building2 size={32} />
          </div>

          <div>
            <h1 className="text-2xl font-bold">
              SmartMall
            </h1>

            <p className="text-slate-400 text-sm">
              Administration Portal
            </p>
          </div>

        </div>

        <div>

          <p className="text-blue-400 font-semibold
            tracking-widest text-sm mb-5">
            SMART MALL MANAGEMENT
          </p>

          <h2 className="text-5xl xl:text-6xl
            font-bold leading-tight mb-6">

            Manage your mall
            <span className="block text-blue-400">
              smarter.
            </span>

          </h2>

          <p className="text-slate-400 text-lg
            max-w-lg mb-12">

            One centralized platform for business
            operations, indoor navigation and
            parking management.

          </p>

          <div className="space-y-5">

            {features.map((feature) => (

              <div
                key={feature.title}
                className="flex items-center gap-4"
              >

                <div className="bg-slate-800
                  rounded-lg p-3">

                  <feature.icon
                    size={22}
                    className="text-blue-400"
                  />

                </div>

                <span className="text-slate-200">
                  {feature.title}
                </span>

              </div>

            ))}

          </div>

        </div>

        <p className="text-sm text-slate-500">
          © 2026 SmartMall. All rights reserved.
        </p>

      </section>

      {/* Right Section */}

      <section className="flex items-center
        justify-center bg-slate-50 p-6 sm:p-12">

        <div className="w-full max-w-md">

          <div className="bg-white border
            border-slate-200 rounded-2xl
            shadow-sm p-8 sm:p-10">

            <div className="bg-blue-50 w-14 h-14
              flex items-center justify-center
              rounded-xl mb-6">

              <ShieldCheck
                size={30}
                className="text-blue-600"
              />

            </div>

            <h2 className="text-3xl font-bold
              text-slate-900">

              Welcome back

            </h2>

            <p className="text-slate-500 mt-2 mb-8">

              Sign in to your SmartMall admin account.

            </p>

            {error && (

              <div
                role="alert"
                className="flex items-center gap-3
                bg-red-50 border border-red-200
                text-red-700 rounded-lg p-3 mb-6
                text-sm"
              >

                <AlertCircle
                  size={20}
                  className="shrink-0"
                />

                {error}

              </div>

            )}

            <form
              onSubmit={handleSubmit}
              className="space-y-6"
            >

              {/* Username */}

              <div>

                <label
                  htmlFor="username"
                  className="block text-sm font-semibold
                  text-slate-700 mb-2"
                >
                  Username
                </label>

                <div className="relative">

                  <User className="absolute left-4
                    top-1/2 -translate-y-1/2
                    text-slate-400" size={19} />

                  <input
                    id="username"
                    type="text"
                    autoComplete="username"
                    value={username}
                    onChange={(e) =>
                      setUsername(e.target.value)
                    }
                    placeholder="Enter your username"
                    required
                    disabled={loading}
                    className="w-full border
                    border-slate-300 rounded-lg
                    py-3.5 pl-12 pr-4 outline-none
                    focus:ring-2 focus:ring-blue-500
                    focus:border-blue-500"
                  />

                </div>

              </div>

              {/* Password */}

              <div>

                <label
                  htmlFor="password"
                  className="block text-sm font-semibold
                  text-slate-700 mb-2"
                >
                  Password
                </label>

                <div className="relative">

                  <Lock className="absolute left-4
                    top-1/2 -translate-y-1/2
                    text-slate-400" size={19} />

                  <input
                    id="password"
                    type={showPassword
                      ? "text"
                      : "password"
                    }
                    autoComplete="current-password"
                    value={password}
                    onChange={(e) =>
                      setPassword(e.target.value)
                    }
                    placeholder="Enter your password"
                    required
                    disabled={loading}
                    className="w-full border
                    border-slate-300 rounded-lg
                    py-3.5 pl-12 pr-12 outline-none
                    focus:ring-2 focus:ring-blue-500
                    focus:border-blue-500"
                  />

                  <button
                    type="button"
                    aria-label={showPassword
                      ? "Hide password"
                      : "Show password"
                    }
                    onClick={() =>
                      setShowPassword(!showPassword)
                    }
                    className="absolute right-4 top-1/2
                    -translate-y-1/2 text-slate-400
                    hover:text-slate-700"
                  >

                    {showPassword
                      ? <EyeOff size={20} />
                      : <Eye size={20} />
                    }

                  </button>

                </div>

              </div>

              {/* Login Button */}

              <button
                type="submit"
                disabled={loading}
                className="w-full flex items-center
                justify-center gap-2 bg-blue-600
                hover:bg-blue-700 text-white
                font-semibold rounded-lg py-3.5
                transition disabled:opacity-60
                disabled:cursor-not-allowed"
              >

                {loading && (
                  <LoaderCircle
                    size={20}
                    className="animate-spin"
                  />
                )}

                {loading ? "Signing in..." : "Sign In"}

              </button>

            </form>

            <div className="flex items-center
              justify-center gap-2 text-slate-400
              text-xs mt-8">

              <ShieldCheck size={16} />

              Authorized personnel only

            </div>

          </div>

          <p className="text-center text-slate-400
            text-xs mt-6">

            SmartMall Administration System

          </p>

        </div>

      </section>

    </div>
  );
}