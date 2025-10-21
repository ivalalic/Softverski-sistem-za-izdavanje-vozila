using DBBroker;

namespace SystemOperations
{
    public abstract class SystemOperationBase //nikad nam ne treba ona da se instancira vec sve ostale konkretne operacije
    {
        protected BrokerBP broker;

        public SystemOperationBase()
        {
            broker = new BrokerBP();
        }
        //svaka sistemska operacija se izvrsava na isti nacin, template method pattern
        public void ExecuteTemplate()
        {
            try
            {
                broker.OpenConnection();
                broker.BeginTransaction();

                ExecuteConcreteOperation();

                broker.Commit();
            }
            catch (Exception ex)
            {
                broker.Rollback();
                throw;
            }
            finally
            {
                broker.CloseConnection();
            }
        }

        protected abstract void ExecuteConcreteOperation();
    }
}
