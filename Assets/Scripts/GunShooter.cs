
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

[RequireComponent(typeof(XRGrabInteractable))]
public class GunShooter : MonoBehaviour
{
    [Header("Strzelanie")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Efekty trafienia")]
    [SerializeField] private GameObject hitMarkerPrefab;

    [Header("Interfejs")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;

    [Header("Runda")]
    [SerializeField] private float roundDuration = 20f;

    private XRGrabInteractable grabInteractable;
    private AudioSource gunAudio;

    private readonly List<GameObject> hitMarkers = new List<GameObject>();

    private int totalScore = 0;
    private float timeRemaining;
    private bool roundStarted = false;
    private bool roundFinished = false;
    public event Action<int> RoundEnded;
    public event Action RoundRestarted;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        gunAudio = GetComponent<AudioSource>();

        timeRemaining = roundDuration;

        if (timeText != null)
            timeText.text = $"CZAS: {Mathf.CeilToInt(timeRemaining)}";
    }

    private void OnEnable()
    {
        grabInteractable.activated.AddListener(Shoot);
    }

    private void OnDisable()
    {
        grabInteractable.activated.RemoveListener(Shoot);
    }

    private void Update()
    {
        if (!roundStarted || roundFinished)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            roundFinished = true;

            if (timeText != null)
                timeText.text = "KONIEC!";

            Debug.Log($"KONIEC RUNDY! WYNIK: {totalScore}");

            RoundEnded?.Invoke(totalScore);

            return;
        }

        if (timeText != null)
            timeText.text = $"CZAS: {Mathf.CeilToInt(timeRemaining)}";
    }

    private void Shoot(ActivateEventArgs args)
    {
        if (roundFinished)
            return;

        if (!roundStarted)
        {
            roundStarted = true;
            Debug.Log("START RUNDY!");
        }

        if (muzzlePoint == null)
        {
            Debug.LogWarning("Nie przypisano MuzzlePoint!");
            return;
        }

        if (gunAudio != null && gunAudio.clip != null)
        {
            gunAudio.PlayOneShot(gunAudio.clip);
        }

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (Physics.Raycast(
            muzzlePoint.position,
            muzzlePoint.forward,
            out RaycastHit hit,
            maxDistance))
        {
            TargetScoring target =
                hit.collider.GetComponent<TargetScoring>();

            if (target != null)
            {
                int points = target.GetPoints(hit.point);
                totalScore += points;

                if (scoreText != null)
                    scoreText.text = $"WYNIK: {totalScore}";

                CreateHitMarker(hit, target.transform, points);

                Debug.Log(
                    $"TARCZA: +{points} pkt | SUMA: {totalScore}");
            }
            else
            {
                Debug.Log("TRAFIONO: " + hit.collider.name);
            }
        }
        else
        {
            Debug.Log("PUDLO");
        }
    }

    private void CreateHitMarker(
        RaycastHit hit,
        Transform targetTransform,
        int points)
    {
        if (hitMarkerPrefab == null)
            return;

        // Pierœcienie znajduj¹ siê przed powierzchni¹ tablicy.
        // Dlatego ustawiamy œlad na odpowiedniej g³êbokoœci.
        float offset = 0.01f;

        if (points == 10)
            offset = 0.17f;
        else if (points >= 5)
            offset = 0.13f;
        else if (points >= 1)
            offset = 0.09f;

        GameObject marker = Instantiate(
            hitMarkerPrefab,
            hit.point + hit.normal * offset,
            Quaternion.identity
        );

        // Œlad porusza siê razem z tarcz¹.
        marker.transform.SetParent(targetTransform, true);

        hitMarkers.Add(marker);
    }

    public void RestartRound()
    {
        // Usuwamy œlady poprzedniej rundy.
        foreach (GameObject marker in hitMarkers)
        {
            if (marker != null)
                Destroy(marker);
        }

        hitMarkers.Clear();

        totalScore = 0;
        timeRemaining = roundDuration;

        roundStarted = false;
        roundFinished = false;

        if (scoreText != null)
            scoreText.text = "WYNIK: 0";

        if (timeText != null)
            timeText.text = $"CZAS: {Mathf.CeilToInt(roundDuration)}";

        Debug.Log("Runda zresetowana!");
        RoundRestarted?.Invoke();
    }
}
