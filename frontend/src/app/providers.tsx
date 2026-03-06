import { PropsWithChildren } from "react";
import { AuthProvider } from "../shared/store/authStore";

export const AppProviders = ({ children }: PropsWithChildren) => {
  return <AuthProvider>{children}</AuthProvider>;
};
