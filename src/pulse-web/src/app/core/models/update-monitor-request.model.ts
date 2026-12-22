export interface UpdateMonitorRequest {
  name: string;
  targetUrl: string;
  checkIntervalSeconds: number;
  timeoutSeconds: number;
  expectedStatusCode: number;
  isEnabled: boolean;
}
