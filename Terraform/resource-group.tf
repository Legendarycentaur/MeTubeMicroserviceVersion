#
# Creates a resource group for FlixTube in your Azure account.
#
resource "azurerm_resource_group" "main" {
  name     = var.app_name
  location = var.location
}

resource "azurerm_user_assigned_identity" "main" {
  location            = azurerm_resource_group.main.location
  name                = "userassignedidentity"
  resource_group_name = azurerm_resource_group.main.name
}