public class Main {
    static class Work implements Runnable {
        private final long millis;
        Work(long millis) { this.millis = millis; }
        @Override public void run() {
            try { Thread.sleep(millis); } catch (InterruptedException e) { Thread.currentThread().interrupt(); }
        }
    }

    static Thread make(ThreadGroup group, String name, int priority, long millis) {
        Thread t = new Thread(group, new Work(millis), name);
        t.setDaemon(true);           
        t.setPriority(priority);    
        t.start();
        return t;
    }

    public static void main(String[] args) throws Exception {
        ThreadGroup main = new ThreadGroup("Main");

        ThreadGroup G1 = new ThreadGroup(main, "G1");
        ThreadGroup G3 = new ThreadGroup(G1, "G3");

        ThreadGroup G2 = new ThreadGroup(main, "G2");

        make(G3, "Thf", 3, 10);
        make(G3, "Thb", 7,5000 );
        make(G3, "Thc", 3, 5000);
        make(G3, "Thd", 3, 5000);

        make(G1, "ThA", 3, 5000);

        make(G2, "Th8", 3, 5000);
        make(G2, "Th9", 4, 5000);
        make(G2, "Th3", 3, 5000);

        make(main, "Th1", 3, 5000);
        make(main, "Th2", 3, 5000);

        System.out.println("=== Structura thread-urilor (list) ===");
        main.list(); 

        Thread.sleep(200); 
    }
}