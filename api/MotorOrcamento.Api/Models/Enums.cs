namespace MotorOrcamento.Api.Models;

// Os enums são gravados como texto no banco (ver AppDbContext), o que deixa os dados legíveis.
public enum Porte { Pequena, Media, Grande }
public enum Moeda { BRL, USD, EUR }
public enum NivelEquipe { Junior, Pleno, Senior }
public enum Criticidade { Nenhum, Baixo, Medio, Alto, Urgente }
