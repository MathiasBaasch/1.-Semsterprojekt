/* Context class to hold all context relevant to a session.
 */

class Context
{
    Space current;
    bool done = false;

    public Context(Space path)
    {
        current = path;
    }

    public Space GetCurrent()
    {
        return current;
    }

    public void Transition(string direction)
    {
        Space next = current.FollowEdge(direction);
        if (next == null)
        {
            Console.WriteLine("You are confused, and walk in a circle looking for '" + direction + "'. In the end you give up 😩");
        }

        else
        {
            current.Goodbye();
            current = next;


            if (current.GetName().Trim().ToLower() != "vurdering")
            {
                current.Welcome();
            }
            else
            {
                done = true; // afslutter spillet
            }
        }
    }

    public void MakeDone()
    {
        done = true;
    }

    public bool IsDone()
    {
        return done;
    }
}

