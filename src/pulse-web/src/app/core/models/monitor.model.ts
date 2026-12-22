export interface Monitor {
  id: string;
  name: string;
  targetUrl: string;
  checkIntervalSeconds: number;
  timeoutSeconds: number;
  expectedStatusCode: number;
  isEnabled: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}
