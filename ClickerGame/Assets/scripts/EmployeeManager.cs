using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EmployeeManager : MonoBehaviour
{
    public int startingEmployeeCount;
    [SerializeField] int numberOfEmployees = 0;
    [SerializeField] int aiEmployees = 0;

    //Use a setter to make this never negative.
    public int[] employeeMentalStages = {0,0,0,0,0};

    public float duration = 30;

    [System.Serializable]
    public struct TransitionRecord
    {
        public float timerAtTransition;
        public int amountOfEmployees;
    }

    [SerializeField] List<List<TransitionRecord>> records = new List<List<TransitionRecord>>();

    [SerializeField] AudioClip fireSFX;

    private AudioSource source;

    public bool justFired = false;
    //This is a brute force fix for a glitch
    
    //need a LIST of transition records

    //When firing an amount, it goes to the oldest employees and will destroy the Transition record if it is
    //Less than or equal to the fired amount, it is deleted. If the amount fired is less than an amount in a transition
    //record, then it deducts the value from the amount of employees that you fired
    //For example, transitionRecord says 20 employed switched. You fire 12. It changes amount of employees to 8.


    public void TransferRecord(int amount,int index)
    {
        //passing 4 is bad. i + 1 = 4 thus out of range.
        TransitionRecord newRecord;
        newRecord.amountOfEmployees = amount;
        newRecord.timerAtTransition = Time.time + duration;
        if (index != records.Count)
            records[index].Add(newRecord);
        employeeMentalStages[index]+= amount;
    }
    public void AddHumanEmployees(int amount)
    {
        TransitionRecord newRecord;
        newRecord.amountOfEmployees = amount;
        newRecord.timerAtTransition = Time.time + duration;
        records[0].Add(newRecord);
        employeeMentalStages[0]+= amount;
        numberOfEmployees += amount;
    }


    public void IncreaseMentalState()
    {
        //become a for loop
        for (int i = 0; i < employeeMentalStages.Count() - 1;i++)//count - 1 cause you dont need to do this for the 5th
        if (records[i].Count != 0)
        {
            if (records[i][0].timerAtTransition + duration < Time.time)
            {
                employeeMentalStages[i] -= records[i][0].amountOfEmployees;
                TransferRecord(records[i][0].amountOfEmployees,i+1);//i + 1 breaks this
                records[i].RemoveAt(0);
            }
        }

    }

    void Start()
    {
        for (int i = 0; i < employeeMentalStages.Count() - 1; i++)
        {
            records.Add(new List<TransitionRecord>());
        }
        AddHumanEmployees(startingEmployeeCount);
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        IncreaseMentalState();
    }

    public int GetHumanEmployees()
    {
        return numberOfEmployees;
    }

    public int GetAIEmployees()
    {
        return aiEmployees;
    }

    public void FireEmployees(int index)
    {
        if (employeeMentalStages[index] != 0)
        {
            justFired = true;
            int amount = employeeMentalStages[index];
            employeeMentalStages[index] = 0;
            numberOfEmployees -= amount;
            FindAnyObjectByType<PlaythroughStats>().workersFired += amount;
            source.Stop();
            source.PlayOneShot(fireSFX);
            StartCoroutine(EndFireVariable());
            
            if (index != 4)
            {
                records[index].Clear();
                Debug.Log(records[index].Count);
            }
        }
    }

    IEnumerator EndFireVariable()
    {
        yield return new WaitForEndOfFrame();
        justFired = false;
    }


}
