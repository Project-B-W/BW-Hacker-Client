using System;
using System.Collections.Concurrent;
using UnityEngine;

/// <summary>
/// UDP 수신 스레드에서 발생한 이벤트를 Unity 메인 스레드로 넘긴다.
/// 백그라운드 스레드에서 Enqueue, 메인 스레드 Update에서 실행.
/// </summary>
public sealed class NetworkMainThreadDispatcher : MonoBehaviour
{
    private static readonly ConcurrentQueue<Action> PendingActions = new ConcurrentQueue<Action>();
    private static NetworkMainThreadDispatcher instance;

    // 백그라운드/메인 스레드 모두에서 안전하게 호출 가능.
    // instance가 없어도 큐에 넣어두면 나중에 instance가 생기면 처리된다.
    public static void Enqueue(Action action)
    {
        if (action != null)
        {
            PendingActions.Enqueue(action);
        }
    }

    // 반드시 메인 스레드에서 호출. 이미 존재하면 아무것도 하지 않는다.
    public static void EnsureExists()
    {
        if (instance != null)
        {
            return;
        }

        var go = new GameObject(nameof(NetworkMainThreadDispatcher));
        DontDestroyOnLoad(go);
        instance = go.AddComponent<NetworkMainThreadDispatcher>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        while (PendingActions.TryDequeue(out Action action))
        {
            try
            {
                action.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
