using System;

// Import the Microsoft testing framework
using Microsoft.VisualStudio.TestTools.UnitTesting;

// Define the test class for PriorityQueue
[TestClass]

public class PriorityQueueTests
{
    // Check whether the highest priority is removed first
    [TestMethod]
    // Scenario: Add Apple (2), Mango (5), and Orange (3)
    // Expected Result: Mango, Orange, Apple
    // Defect(s) Found: Original implementation did not remove returned items
    // Test Result: Expected to PASS after correcting Dequeue
  
    public void TestPriorityQueue_1()
    {
        // Create a new priority queue
        var priorityQueue = new PriorityQueue();

        // Add three items with different priorities
        // Add Apple with priority 2
        priorityQueue.Enqueue("Apple", 2);

        // Add Mango with priority 5
        priorityQueue.Enqueue("Mango", 5);

        // Add Orange with priority 3
        priorityQueue.Enqueue("Orange", 3);

        // Verify that Mango; the highest priority is removed first
        Assert.AreEqual("Mango", priorityQueue.Dequeue());

        // Verify that Orange; the next priority item, is removed second
        Assert.AreEqual("Orange", priorityQueue.Dequeue());

        // Verify that Apple; the lowest priority item, is removed last
        Assert.AreEqual("Apple", priorityQueue.Dequeue());
    }

    // Check whether the last item is removed first
    [TestMethod]
    // Scenario: Add Apple (2), Mango (5), and Banana (10)
    // Expected Result: Banana should be removed first
    // Defect(s) Found: Original loop stopped before examining the last item  
    // Test Result: Expected to PASS after correcting the loop
    
    public void TestPriorityQueue_2()
    {
        // Create a new priority queue
        var priorityQueue = new PriorityQueue();

        // Add three items with different priorities
        // Add Apple with priority 2
        priorityQueue.Enqueue("Apple", 2);

        // Add Mango with priority 5
        priorityQueue.Enqueue("Mango", 5);

        // Add Banana with priority 10
        priorityQueue.Enqueue("Banana", 10);

        // Verify that, banana, the item with the highest priority, is removed first
        Assert.AreEqual("Banana", priorityQueue.Dequeue());

        // Verify that Mango, the next priority item, is removed next
        Assert.AreEqual("Mango", priorityQueue.Dequeue());

        // Verify that Apple, the lowest priority item, is removed last
        Assert.AreEqual("Apple", priorityQueue.Dequeue());
    }

    // Check how equal priorities are handled
    [TestMethod]
    // Scenario: Add Apple (5) before Mango (5)
    // Expected Result: Apple should be removed before Mango
    // Defect(s) Found: Original implementation did not define stable tie handling
    // Test Result: Expected to PASS with the corrected comparison operator   
    
    public void TestPriorityQueue_3()
    {
        // Create a new priority queue
        var priorityQueue = new PriorityQueue();

        // Add two items with equal priorities
        // Add Apple with priority 5
        priorityQueue.Enqueue("Apple", 5);

        // Add Mango with priority 5
        priorityQueue.Enqueue("Mango", 5);

        // Verify that Apple, the first item added with priority 5, is removed first
        Assert.AreEqual("Apple", priorityQueue.Dequeue());

        // Verify that Mango, the second item added with priority 5, is removed second
        Assert.AreEqual("Mango", priorityQueue.Dequeue());
    }
    
    // Check the behavior of an empty queue
    [TestMethod]
    // Scenario: Call Dequeue without adding any items
    // Expected Result: InvalidOperationException with the correct message
    // Defect(s) Found: The original implementation already handled this case
    // Test Result: Expected to PASS  
    
    public void TestPriorityQueue_4()
    {
        // Create an empty priority queue
        var priorityQueue = new PriorityQueue();

        // Verify that Dequeue throws the expected exception.
        var exception = Assert.ThrowsException<InvalidOperationException>(
            () => priorityQueue.Dequeue()
        );

        // Verify that the exception message is correct.
        Assert.AreEqual("The queue is empty.", exception.Message);
    }
}