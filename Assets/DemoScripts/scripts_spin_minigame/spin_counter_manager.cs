using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

// Length - 8 = indicated item : initial indicated = 8(itemcount) - 8 = 0th entry.
// indicated ->  size = 142, 142 at 0,0
// normal -> size = 120, 120
// second offset x = 140

public class SpinCounterManager : MonoBehaviour
{
    private const int COUNTER_MAX_ITEMS = 15; // Maximum number of items to display in the spin counter.

    [Header("TEST Animation Settings")]
    // These values can be fixed.
    [FormerlySerializedAs("ingoing_duration")]
    [SerializeField] private float _ingoingDuration = 0.8f;

    [FormerlySerializedAs("ingoing_delay")]
    [SerializeField] private float _ingoingDelay = 0.3f;

    [FormerlySerializedAs("outgoing_duration")]
    [SerializeField] private float _outgoingDuration = 0.5f;

    [FormerlySerializedAs("outgoing_delay")]
    [SerializeField] private float _outgoingDelay = 0.0f;

    [FormerlySerializedAs("ingoing_text_unfade_delay")]
    [SerializeField] private float _ingoingTextUnfadeDelay = 0.6f;

    [FormerlySerializedAs("outgoing_text_unfade_delay")]
    [SerializeField] private float _outgoingTextUnfadeDelay = 0.4f;

    [Header("References")]
    [FormerlySerializedAs("spin_counter_item_prefab")]
    [SerializeField] private GameObject _spinCounterItemPrefab;

    [FormerlySerializedAs("prefab_counter_image")]
    [SerializeField] private GameObject _prefabCounterImage;

    [FormerlySerializedAs("prefab_counter_text")]
    [SerializeField] private GameObject _prefabCounterText;

    [FormerlySerializedAs("ref_spin_counter_masked_container_images")]
    [SerializeField] private GameObject _refSpinCounterMaskedContainerImages;

    [FormerlySerializedAs("ref_spin_counter_masked_container_texts")]
    [SerializeField] private GameObject _refSpinCounterMaskedContainerTexts;

    [Header("Audio")]
    [FormerlySerializedAs("ref_audio_source")]
    [SerializeField] private AudioSource _refAudioSource;

    [FormerlySerializedAs("ref_audio_clip_spin_counter_increment")]
    [SerializeField] private AudioClip _refAudioClipSpinCounterIncrement;

    public void ResetSpinCounter(int _safePerRounds, int _superPerRounds)
    {
        // Clear existing items
        foreach (Transform _child in _refSpinCounterMaskedContainerImages.transform) Destroy(_child.gameObject);
        foreach (Transform _child in _refSpinCounterMaskedContainerTexts.transform) Destroy(_child.gameObject);

        for (int _i = 0; _i < 8; _i++)
        {
            GameObject _itemImage = Instantiate(
                _prefabCounterImage,
                _refSpinCounterMaskedContainerImages.transform
            );

            GameObject _itemText = Instantiate(
                _prefabCounterText,
                _refSpinCounterMaskedContainerTexts.transform
            );

            RectTransform _rectImage = _itemImage.GetComponent<RectTransform>();
            RectTransform _rectText = _itemText.GetComponent<RectTransform>();

            _itemText.GetComponentInChildren<TMP_Text>().text = (_i + 1).ToString(); // Set the text to the round number (1-based index)

            // TODO: POSITIONING SHOULD RESPECT THE MASKED CONTAINER'S SIZE AND ANCHOR POINTS, NOT HARDCODED VALUES

            if (_i == 0)
            {
                _rectImage.anchoredPosition = new Vector2(0f, 0f);
                _rectText.anchoredPosition = new Vector2(0f, 0f);

                //_itemImage.GetComponent<Image>().enabled = true; // Enable the first item
                //_itemImage.GetComponent<RectTransform>().sizeDelta = new Vector2(142f, 142f); // Scale the first item to be larger
                _itemText.GetComponentInChildren<TMP_Text>().color = new Color(0.05f, 0.05f, 0.05f, 1); // Darker if indicated
            }
            else
            {
                _rectImage.anchoredPosition = new Vector2(140f + 120f * (_i - 1), 0f);
                _rectText.anchoredPosition = new Vector2(140f + 120f * (_i - 1), 0f);

                //_itemImage.GetComponent<Image>().enabled = false; // Disable Background

                _itemText.GetComponentInChildren<TMP_Text>().color = DetermineTextColor(_i + 1, _safePerRounds, _superPerRounds);
            }

            _itemImage.GetComponent<Image>().color = DetermineBackgroundColor(_i + 1, _safePerRounds, _superPerRounds);
        }
    }

    public void Increment(int _newRound, int _safePerRounds, int _superPerRounds)
    {
        CreateAndAddNewItem(_newRound + 7, _safePerRounds, _superPerRounds);

        for (int _i = 0; _i < _refSpinCounterMaskedContainerImages.transform.childCount; _i++)
        {
            GameObject _childImage = _refSpinCounterMaskedContainerImages.transform.GetChild(_i).gameObject;
            GameObject _childText = _refSpinCounterMaskedContainerTexts.transform.GetChild(_i).gameObject;
            RectTransform _rectItemImage = _childImage.GetComponent<RectTransform>();
            RectTransform _rectItemText = _childText.GetComponent<RectTransform>();

            if (_refSpinCounterMaskedContainerImages.transform.childCount - 8 == _i) // Ingoing
            {
                // Move the ingoing item image.
                _rectItemImage.DOAnchorPosX(_rectItemImage.anchoredPosition.x - 140f, _ingoingDuration).SetLink(_childImage)
                .SetEase(Ease.OutSine)
                .SetDelay(_ingoingDelay);

                // Move the ingoing item text. Process is divided into two parts to allow for a slight delay before the second movement, creating a more dynamic effect.
                _rectItemText.DOAnchorPosX(_rectItemText.anchoredPosition.x - 70f, _ingoingDuration / 2f).SetLink(_childText)
                .OnComplete(() =>
                {
                    _rectItemText.DOAnchorPosX(_rectItemText.anchoredPosition.x - 70f, _ingoingDuration / 2f)
                    .SetEase(Ease.OutSine)
                    .SetDelay(0.2f);
                });

                // Fade out the ingoing item text.
                _childText.GetComponent<TMP_Text>().DOFade(0f, 0.1f).SetLink(_childText)
                .OnComplete(() =>
                {
                    // After fading out, change the color of the ingoing item text to the new indicated color.
                    Color _color = DetermineTextColor(_newRound, _safePerRounds, _superPerRounds, true);
                    _color.a = 0f; // Set alpha to 0 for fade-in effect
                    _childText.GetComponent<TMP_Text>().color = _color;
                });

                // Unfade the ingoing item text.
                _childText.GetComponent<TMP_Text>().DOFade(1f, 0.3f).SetDelay(_ingoingTextUnfadeDelay).SetLink(_childText)
                .OnComplete(() =>
                {
                    // Play the audio clip after the ingoing item text has fully unfaded.
                    // I added this, but feels uncessary.
                    // TODO: Some kind of sfx that indicates the counter bar moving should exist somewhere.
                    _refAudioSource.PlayOneShot(_refAudioClipSpinCounterIncrement);
                });
            }
            else if (_refSpinCounterMaskedContainerImages.transform.childCount - 8 - 1 == _i) // Outgoing
            {
                // Move the outgoing item image.
                _rectItemImage.DOAnchorPosX(_rectItemImage.anchoredPosition.x - 140f, _outgoingDuration)
                .SetLink(_childImage)
                .SetEase(Ease.Linear)
                .SetDelay(_outgoingDelay);

                // Move the outgoing item text.
                _rectItemText.DOAnchorPosX(_rectItemText.anchoredPosition.x - 140f, 0.8f)
                .SetLink(_childText)
                .SetEase(Ease.OutSine)
                .SetDelay(_outgoingDelay);

                // Fade out the outgoing item text and then change its color to the new indicated color.
                _childText.GetComponent<TMP_Text>().DOFade(0f, 0.2f).SetLink(_childText)
                .OnComplete(() =>
                {
                    _childText.GetComponent<TMP_Text>().color = new Color(0.9f, 0.9f, 0.9f, 0);
                });

                // Unfade the outgoing item text.
                _childText.GetComponent<TMP_Text>().DOFade(1f, 0.3f).SetDelay(_outgoingTextUnfadeDelay).SetLink(_childText);
            }
            else // Others
            {
                _rectItemImage.DOAnchorPosX(_rectItemImage.anchoredPosition.x - 120f, 0.8f).SetLink(_childImage)
                .SetEase(Ease.OutSine);

                _rectItemText.DOAnchorPosX(_rectItemText.anchoredPosition.x - 120f, 0.8f).SetLink(_childText)
                .SetEase(Ease.OutSine);
            }
        }
    }

    private void CreateAndAddNewItem(int _index, int _safePerRounds, int _superPerRounds)
    {
        GameObject _itemImage = Instantiate(
                _prefabCounterImage,
                _refSpinCounterMaskedContainerImages.transform
            );

        GameObject _itemText = Instantiate(
            _prefabCounterText,
            _refSpinCounterMaskedContainerTexts.transform
        );

        RectTransform _rectImage = _itemImage.GetComponent<RectTransform>();
        RectTransform _rectText = _itemText.GetComponent<RectTransform>();

        _rectImage.anchoredPosition = new Vector2(140f + 120f * 7, 0f); // Always place outside the visible area to the right
        _rectText.anchoredPosition = new Vector2(140f + 120f * 7, 0f); // Always place outside the visible area to the right

        _itemText.GetComponentInChildren<TMP_Text>().text = _index.ToString();
        _itemText.GetComponentInChildren<TMP_Text>().color = DetermineTextColor(_index, _safePerRounds, _superPerRounds);
        _itemImage.GetComponent<Image>().color = DetermineBackgroundColor(_index, _safePerRounds, _superPerRounds);

        if (_refSpinCounterMaskedContainerImages.transform.childCount > COUNTER_MAX_ITEMS)
        {
            // Remove the oldest item if there are more than 15 items.
            Destroy(_refSpinCounterMaskedContainerImages.transform.GetChild(0).gameObject);
            Destroy(_refSpinCounterMaskedContainerTexts.transform.GetChild(0).gameObject);
        }
    }

    private Color DetermineTextColor(int _index, int _safePerRounds, int _superPerRounds, bool _isIndicated = false)
    {
        if (_index % _superPerRounds == 0) // Super Zone
        {
            return new Color(1f, 0.79f, 0.43f, 1);
        }

        if (_index % _safePerRounds == 0) // Safe Zone
        {
            return new Color(0.53f, 0.79f, 0.51f, 1);
        }

        // Risk Zone
        return _isIndicated ? new Color(0.05f, 0.05f, 0.05f, 1) : new Color(0.9f, 0.9f, 0.9f, 1); // Darker if indicated
    }

    private Color DetermineBackgroundColor(int _index, int _safePerRounds, int _superPerRounds)
    {
        if (_index % _superPerRounds == 0) // Super Zone
        {
            return new Color(0.7f, 0.39f, 0, 1);
        }

        if (_index % _safePerRounds == 0) // Safe Zone
        {
            return new Color(0.277f, 0.54f, 0, 1);
        }

        // Risk Zone
        return new Color(1, 1, 1, 1); // White for risk zone
    }
}