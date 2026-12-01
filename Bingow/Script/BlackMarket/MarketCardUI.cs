using Godot;

public partial class MarketCardUI : Control
{
    [Export] private TextureRect iconRect;
    [Export] private Label nameLabel;
    [Export] private Label descriptionLabel;
    [Export] private Label quantityLabel;

    public void SetOffer(MarketInventory.MarketOffer offer)
    {
        iconRect.Texture = offer.pBallRes.texture;

        nameLabel.Text = offer.pBallRes.ballName.ToString(); 
        descriptionLabel.Text = offer.pBallRes.ballDesc;

        quantityLabel.Text = $"x{offer.pBallQuantity}";

    }
}