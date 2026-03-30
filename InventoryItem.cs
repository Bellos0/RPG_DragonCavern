using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler

/*
 * Script nay tuong tac nen cac item ben trong tung o cua inventory,
 * cac chuc nang keo tha duoc xuat hien trong scipt nay.
 */

{
    public Image image;
    [SerializeField] public Text countText;  //hine thi so luong item trong inventory.


    [HideInInspector] public Item item;
    [HideInInspector] public int count = 1;
    [HideInInspector] public Transform parentAfterDrag;


    /*
     * thuc te khi thuc hien keo tha object thi object do se bi cac object khac che di.
     * cai nay do dac trung UI trong Unity.
     * boi vay ta su dung 1 bien parentAfterDrag de luu vi tri ban dau cua object tai onbegindrag, sau do khi onEndDrag thi ta se set parantAferDrad ve vi tri ban dau cua no, hay o tren cung trong thu tu hien thi cua UI Unity.
     */


    // su dung cai nay de tao item tu dong kieu mac dinh, vao game la co san do luon.
    //private void Start()
    //{
    //    InitialiseItem(item);
    //}



    /// <summary>
    /// khoi tao item trong inventory toolbar.
    /// item = newItem, cai nay de su dung dung button de test tao item trong inventory slot, tu dong dien vao cac slot con trong thong qua inventory Manager
    /// </summary>
    /// <param name="newItem"></param>
    public void InitialiseItem(Item newItem)
    {
        item = newItem;
        image.sprite = newItem.image;// hien thi hinh anh cua item thay cho set mac dinh cua image inventoryitem.
        RefreshCountItem();
    }

    public void RefreshCountItem()
    {
        countText.text = count.ToString();
        bool countShow = count > 1;
        countText.gameObject.SetActive(countShow);
    }


    void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Begin Drag");
        parentAfterDrag = transform.parent; // set cho parentafterdrag la vi tri ban dau cua object minh tuong tac, luu lai vi tri cuc bo ban dau cua object. no se duoc su dung sau khi qua trinh drag ket thuc, de set lai parent cua object ve vi tri ban dau cua no, hay o tren cung trong thu tu hien thi cua UI Unity.
        transform.SetParent(transform.root); // set lam cha(parent) cho object, o day la object duoc gan voi script. transform.root se tra ve transform goc cua doi tuong, nhin theo cay thu muc thi no chinh la canvas. boi vay, khi thao tac keo tha thi doi tuong se duoc hien thi tren cung theo thu tu uu tien hien thi trong UI cua unity. no tranh cho truong hop khi keo tha nhung den cac vi tri khac trong canvas thi doi tuong bi che khuat boi doi tuong khac.
        transform.SetAsLastSibling();// sau khi gan cho object(transform) thanh con cua root(canvas to nhat o cay thu muc cua no), thi ta set no la thanh vien cuoi cung duoc ve, thanh vien duoc ve cuoi cung thi se duoc hien thi tren cung trong UI cua unity. 
        image.raycastTarget = false; // tat no di de su kien ondrop co the di xuyen qua, hay co the noi la no mo khoa cho ta tuong tac voi object
    }



    /// <summary>
    /// khi object duoc keo bang chuot, no se bam vao vi tri cua chuot
    /// </summary>
    /// <param name="eventData"></param>
    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition; // set cua object se nhan gia tri cua chuot, de object co the di chuyen cung vi tri cua chuot khi keo item
        Debug.Log("Dragging");
    }

    void IEndDragHandler.OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentAfterDrag); // sau khi ket thuc keo tha thi set lai parent cua obejct ve vi tri ban dau cua no. 
        image.raycastTarget = true; // sau khi ket thuc qua trinh drag va tuong tac bang event ondrop, ta bat lai raycasttarget de ngan cac event tuong tac voi object ngoai y muon cua lap trinh vien
        Debug.Log("End Drag");

    }


}
