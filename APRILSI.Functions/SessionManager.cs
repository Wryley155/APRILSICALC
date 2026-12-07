namespace APRILSI.Functions
{
    public class SessionManager
    {
        private readonly FalsePositionEngine _engine = new();
        private readonly List<CalculationReport> _sessions = [];
        private int _sequence = 1;

        public CalculationReport RunAndStore(SolverParameters parameters)
        {
            CalculationReport report = _engine.Execute(parameters);
            if (report.IsValid)
            {
                report.SessionId = _sequence++;
                report.Timestamp = DateTime.Now;
                _sessions.Add(report);
            }
            return report;
        }

        public List<CalculationReport> FetchAll()
        {
            return [.. _sessions.OrderByDescending(s => s.Timestamp)];
        }

        public CalculationReport? FindById(int sessionId)
        {
            return _sessions.FirstOrDefault(s => s.SessionId == sessionId);
        }

        public CalculationReport ModifySession(int sessionId, SolverParameters updatedParams)
        {
            int idx = _sessions.FindIndex(s => s.SessionId == sessionId);
            if (idx == -1)
            {
                return new CalculationReport
                {
                    IsValid = false,
                    StatusNote = $"Session #{sessionId} not found."
                };
            }

            CalculationReport updated = _engine.Execute(updatedParams);
            if (updated.IsValid)
            {
                updated.SessionId = sessionId;
                updated.Timestamp = DateTime.Now;
                _sessions[idx] = updated;
            }
            return updated;
        }

        public bool RemoveSession(int sessionId)
        {
            var target = _sessions.FirstOrDefault(s => s.SessionId == sessionId);
            return target != null && _sessions.Remove(target);
        }

        public void ClearAll()
        {
            _sessions.Clear();
        }
    }
}