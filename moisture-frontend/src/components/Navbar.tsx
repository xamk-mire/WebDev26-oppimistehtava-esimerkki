import { Link } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export function Navbar() {
  const { user, logout } = useAuth();
  return (
    <div className="navbar bg-base-300 shadow neon">
      <div className="flex-1 gap-4">
        <span className="text-xl font-bold px-2">Plant Dashboard</span>
        {user && (
          <>
            <Link to="/plants" className="btn btn-ghost btn-sm">
              Plants
            </Link>
            <Link to="/devices" className="btn btn-ghost btn-sm">
              Devices
            </Link>
          </>
        )}
      </div>
      <div className="flex-none px-4">
        {user && (
          <div className="flex items-center gap-3">
            <span>{user.name ?? user.email}</span>
            <button className="btn btn-sm btn-outline" onClick={logout}>
              Sign out
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
