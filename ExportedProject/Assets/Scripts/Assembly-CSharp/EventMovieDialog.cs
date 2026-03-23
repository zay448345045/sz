using TMPro;
using UnityEngine;

public class EventMovieDialog : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private TextMeshProUGUI _textBox;

	public Animator GetAnimator()
	{
		return _animator;
	}

	public void SetText(string text)
	{
		_textBox.text = text;
	}
}
