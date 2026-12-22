export interface CreateMonitorRequest {
  name: string;
  targetUrl: string;
  checkIntervalSeconds: number;
  timeoutSeconds: number;
  expectedStatusCode: number;
}
