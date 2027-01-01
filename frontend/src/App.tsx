import { GoogleOAuthProvider } from "@react-oauth/google";
import { RouterProvider } from "react-router/dom";
import { router } from "./app/router";
import { GOOGLE_CLIENT_ID } from "./config/api";

export default function App() {
  return (
    <GoogleOAuthProvider clientId={GOOGLE_CLIENT_ID}>
      <RouterProvider router={router} />
    </GoogleOAuthProvider>
  );
}
