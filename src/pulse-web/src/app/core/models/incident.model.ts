export interface Incident {
  id: string;
  monitorId: string;
  startedAtUtc: string;
  resolvedAtUtc: string | null;
  reason: string;
  isResolved: boolean;
}
