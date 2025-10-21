using SystemOperations;
using Domen;

namespace Server.SystemOperations
{
    public class PrijaviGspSO : SystemOperationBase
    {
        private readonly Gsp g;
        public Gsp Result { get; set; }
        public PrijaviGspSO(Gsp gsp)
        {
            g = gsp;
        }
        protected override void ExecuteConcreteOperation()
        {
            string condition = $"KorisnickoIme = '{g.KorisnickoIme}' AND Sifra = '{g.Sifra}'";
            List<IEntity> listaGspSaUslovom = broker.GetByCondition(g, condition);

            if (listaGspSaUslovom == null || listaGspSaUslovom.Count == 0)
                throw new Exception("Korisničko ime i šifra nisu ispravni.");

            Result = listaGspSaUslovom.OfType<Gsp>().FirstOrDefault();

            if (Result == null)
                throw new Exception("Korisničko ime i šifra nisu ispravni.");

        }
    }
}
