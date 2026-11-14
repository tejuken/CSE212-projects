/// <summary>
/// A basic implementation of a Queue
/// </summary>
public class PersonQueue
{
    private readonly List<Person> _queue = new();

    public int Length => _queue.Count;

    /// <summary>
    /// Add a person to the queue
    /// </summary>
    /// <param name="person">The person to add</param>
    public void Enqueue(Person person)
    {
        // Add the person to the end of the queue
        _queue.Add(person);
    }
    
    public Person Dequeue()
    {
        // Check whether the queue is empty
        if (_queue.Count == 0)
        {
            // Throw an exception if nobody is waiting
            throw new InvalidOperationException("The queue is empty.");
        }

        // Get the first person in the queue
        var person = _queue[0];

        // Remove the first person from the queue
        _queue.RemoveAt(0);

        // Return the person who was removed.
        return person;
    }

    public bool IsEmpty()
    {
        return Length == 0;
    }

    public override string ToString()
    {
        return $"[{string.Join(", ", _queue)}]";
    }
}