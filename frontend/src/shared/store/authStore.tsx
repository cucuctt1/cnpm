import {
  PropsWithChildren,
  createContext,
  useContext,
  useMemo,
  useState
} from "react";
import { AuthUser, LoginResponse, UserRole } from "../types/auth";
import { storage } from "../utils/storage";

interface AuthContextValue {
  user: AuthUser | null;
  token: string | null;
  isAuthenticated: boolean;
  login: (payload: LoginResponse) => void;
  logout: () => void;
  hasRole: (roles: UserRole[]) => boolean;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export const AuthProvider = ({ children }: PropsWithChildren) => {
  const [token, setToken] = useState<string | null>(storage.getToken());
  const [user, setUser] = useState<AuthUser | null>(storage.getUser());

  const login = (payload: LoginResponse) => {
    const authUser: AuthUser = {
      username: payload.username,
      role: payload.role,
      mustChangePassword: payload.mustChangePassword
    };

    setToken(payload.token);
    setUser(authUser);
    storage.setToken(payload.token);
    storage.setUser(authUser);
  };

  const logout = () => {
    setToken(null);
    setUser(null);
    storage.clearToken();
    storage.clearUser();
  };

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      token,
      isAuthenticated: !!token,
      login,
      logout,
      hasRole: (roles) => (user ? roles.includes(user.role) : false)
    }),
    [token, user]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = () => {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used within AuthProvider");
  }

  return context;
};
