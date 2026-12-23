resource "tls_private_key" "jwt" {
  algorithm = "RSA"
  rsa_bits  = 2048
}

resource "random_password" "seed_admin" {
  length  = 32
  special = false
}

locals {
  connection_string = join(";", [
    "Host=127.0.0.1",
    "Port=5432",
    "Database=${local.db_name}",
    "Username=${local.db_user}",
    "Password=${random_password.app.result}",
    "Maximum Pool Size=4",
  ])

  app_config = jsonencode({
    ConnectionStrings__DefaultConnection = local.connection_string
    Jwt__SigningKeyPem                   = tls_private_key.jwt.private_key_pem
    SeedAdmin__Senha                     = random_password.seed_admin.result
  })
}

resource "google_secret_manager_secret" "app_config" {
  secret_id = "autenticacao-service-app-config"
  project   = var.project_id

  labels = {
    service = "autenticacao-service"
  }

  replication {
    auto {}
  }
}

resource "google_secret_manager_secret_version" "app_config" {
  secret      = google_secret_manager_secret.app_config.id
  secret_data = local.app_config

  depends_on = [google_sql_provision_script.grants]
}
