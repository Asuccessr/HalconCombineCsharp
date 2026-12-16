#nullable disable
namespace HalconCombineCsharp.Core
{
    /// <summary>检测统计：总数 / OK / NG / 良率，线程安全（检测线程写、UI 线程读）。</summary>
    public class StatsService
    {
        private readonly object _lock = new object();
        private int _total, _ok, _ng;

        public void Reset()
        {
            lock (_lock) { _total = _ok = _ng = 0; }
        }

        public void Add(bool ok)
        {
            lock (_lock)
            {
                _total++;
                if (ok) _ok++; else _ng++;
            }
        }

        public int Total { get { lock (_lock) return _total; } }
        public int Ok { get { lock (_lock) return _ok; } }
        public int Ng { get { lock (_lock) return _ng; } }
        public double Yield { get { lock (_lock) return _total == 0 ? 0 : (double)_ok / _total; } }
    }
}
