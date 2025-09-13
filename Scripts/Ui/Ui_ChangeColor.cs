using UnityEngine;
using UnityEngine.UI;

public class Ui_ChangeColor : MonoBehaviour
{
    //Image of this Button.
    [SerializeField] Image image;
    //for get All images of other Buttons.
    [SerializeField] Ui_TowerButtons ui_TowerButtons;

    // this method will call on unity Event in Ui Button.
    public void Button_ChangeColor()
    {
        image.color = Color.red;
        foreach (var _image in ui_TowerButtons.images)
        {
            if (_image/*.gameObject.name*/ != image/*.gameObject.name*/)
            {
                ResetColor(_image);
            }
        }
    }
    public void ResetColor(Image _image)
    {
        _image.color = Color.black;
    }
}
