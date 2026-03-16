using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class RequestQueue
{
    private class Request
    {
        public string id;
        public Func<UniTask> action;
    }

    private Queue<Request> queue = new();
    private bool isProcessing;

    public void Enqueue(string id, Func<UniTask> action)
    {
        queue.Enqueue(new Request
        {
            id = id,
            action = action
        });

        if (!isProcessing)
        {
            ProcessQueue().Forget();
        }
    }

    public void Remove(string id)
    {
        var newQueue = new Queue<Request>();

        foreach (var req in queue)
        {
            if (req.id != id)
                newQueue.Enqueue(req);
        }

        queue = newQueue;
    }

    private async UniTask ProcessQueue()
    {
        isProcessing = true;

        while (queue.Count > 0)
        {
            var request = queue.Dequeue();

            await request.action();
        }

        isProcessing = false;
    }
}