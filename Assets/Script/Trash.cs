using System;
using Unity.VisualScripting;
using UnityEngine;

public class Trash : MonoBehaviour
{
    private float lifetime = 10f;
    public bool isInBin = false;
    public float price = 5f;
    public bool isCurrentlyOverlapping;
    
private void Awake()
    {
        price = this.gameObject.name.Replace("(Clone)", "") switch
        {
            "Metal" => 10f,
            "Glass" => 8f,
            "Plastic" => 3f,
            "Paper" => 1f,
            _=> 0f
        };
    }
    private void Update()
    {
        if (isInBin || !Env_manager.instance.currentlyActiveTrash.Contains(this.gameObject)) return;

        lifetime -= Time.deltaTime;

        if (lifetime <= 0f)
        {
            DeactivateTrash();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        if (isInBin || GameState.instance.state != gameState.Playing) return;

        string myTag = this.tag;
        string binTag = collision.gameObject.tag;
        var bin = BinController.instance;

        bool correctBin = false;

        switch (myTag)
        {
            case "Metal":
                correctBin = binTag == "MetalBin";
                if (correctBin) bin.metal.Add(this.gameObject);
                break;

            case "Plastic":
                correctBin = binTag == "PlasticBin";
                if (correctBin) bin.plastic.Add(this.gameObject);
                break;

            case "Paper":
                correctBin = binTag == "PaperBin";
                if (correctBin) bin.paper.Add(this.gameObject);
                break;

            case "Glass":
                correctBin = binTag == "GlassBin";
                if (correctBin) bin.glass.Add(this.gameObject);
                break;
        }

        //temporary punishment and reward
        if (correctBin)
            Player.instance.totalDuit += price;
        else
            // Player.instance.totalDuit -= price;
            return;

        isInBin = true;
        DeactivateTrash();
    }

    private void DeactivateTrash()
    {
        
        if (!Env_manager.instance.currentlyActiveTrash.Contains(this.gameObject))
            return;

        Env_manager.instance.currentlyActiveTrash.Remove(this.gameObject);
        Env_manager.instance.trashObjectPool.Add(this.gameObject);
        this.gameObject.SetActive(false);
    }
}
