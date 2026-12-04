using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LostSignalPuzzle : MonoBehaviour
{
    [Header("UI references (auto-filled by the generator)")]
    public GameObject rootPanel;
    public TMP_Text statusText;
    public TMP_Text decodedText;
    public TMP_Text fragmentsText;
    public TMP_InputField shiftInput;
    public Button decodeButton;
    public Button revealButton;
    public Button restoreButton;
    public Button closeButton;

    private int revealedFragments;
    private bool decoded;

    private readonly string[] fragments =
    {
        "N 55°", "45'", "12.8\"", "NORTH",
        "E 037°", "36'", "48.5\"", "EAST"
    };

    private void Start()
    {
        if (decodeButton != null) decodeButton.onClick.AddListener(Decode);
        if (revealButton != null) revealButton.onClick.AddListener(RevealNextFragment);
        if (restoreButton != null) restoreButton.onClick.AddListener(RestoreLocation);
        if (closeButton != null) closeButton.onClick.AddListener(ClosePuzzle);

        RefreshFragments();
        if (decodedText != null)
            decodedText.text = "Enter the decoder shift, then press DECODE.";
        if (statusText != null)
            statusText.text = "ARCHIVE DAMAGED // 0 OF 8 FRAGMENTS RECOVERED";
    }

    private void Decode()
    {
        int shift;
        if (!int.TryParse(shiftInput != null ? shiftInput.text : "", out shift))
        {
            if (decodedText != null) decodedText.text = "ERROR: ENTER A NUMBER FROM 0 TO 25.";
            return;
        }

        shift = ((shift % 26) + 26) % 26;
        if (shift != 3)
        {
            if (decodedText != null) decodedText.text = "DECODING FAILED. KEY REJECTED.";
            if (statusText != null) statusText.text = "SIGNAL UNSTABLE // CHECK THE KEY";
            return;
        }

        decoded = true;
        if (decodedText != null)
            decodedText.text = "THE SIGNAL BEGINS\n\nDecoder key accepted. Recover the fragments below.";
        if (statusText != null)
            statusText.text = "DECODER ONLINE // FRAGMENTS AVAILABLE";
        if (revealButton != null) revealButton.interactable = true;
    }

    private void RevealNextFragment()
    {
        if (!decoded)
        {
            if (decodedText != null) decodedText.text = "DECODE THE TRANSMISSION FIRST.";
            return;
        }

        if (revealedFragments >= fragments.Length)
        {
            if (decodedText != null) decodedText.text = "ALL FRAGMENTS RECOVERED.";
            return;
        }

        revealedFragments++;
        RefreshFragments();

        if (statusText != null)
            statusText.text = "ARCHIVE RECOVERY // " + revealedFragments + " OF 8 FRAGMENTS RECOVERED";

        if (revealedFragments == fragments.Length && decodedText != null)
            decodedText.text = "ALL DATA RECOVERED.\nRestore the location to finish.";
    }

    private void RestoreLocation()
    {
        if (!decoded || revealedFragments < fragments.Length)
        {
            if (decodedText != null)
                decodedText.text = "RESTORE FAILED. Decode the signal and recover all 8 fragments first.";
            return;
        }

        if (decodedText != null)
            decodedText.text = "SIGNAL LOCATED\n\nN 55° 45' 12.8\"\nE 037° 36' 48.5\"\n\nLOCATION RECOVERED.";
        if (statusText != null)
            statusText.text = "RECOVERY COMPLETE // COORDINATES RESTORED";
        if (restoreButton != null) restoreButton.interactable = false;
        if (revealButton != null) revealButton.interactable = false;
    }

    private void RefreshFragments()
    {
        if (fragmentsText == null) return;

        string output = "RECOVERED FRAGMENTS\n\n";
        for (int i = 0; i < fragments.Length; i++)
        {
            output += (i < revealedFragments)
                ? ("[" + (i + 1).ToString("00") + "] " + fragments[i] + "\n")
                : ("[" + (i + 1).ToString("00") + "] ????????\n");
        }

        fragmentsText.text = output;
        if (revealButton != null) revealButton.interactable = decoded && revealedFragments < fragments.Length;
    }

    public void OpenPuzzle()
    {
        if (rootPanel != null) rootPanel.SetActive(true);
    }

    private void ClosePuzzle()
    {
        if (rootPanel != null) rootPanel.SetActive(false);
    }
}
